namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8595 =
    | Foo of Foo8594
    | Bar

[<RequireQualifiedAccess>]
module Foo8595 =
    let foo: Foo8595 = Foo8595.Foo Foo8594.foo

    let tryGetFoo (foo: Foo8595) : Foo8594 option =
        match foo with
        | Foo8595.Foo foo -> Some foo
        | Foo8595.Bar -> None
