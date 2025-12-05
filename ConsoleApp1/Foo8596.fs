namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8596 =
    | Foo of Foo8595
    | Bar

[<RequireQualifiedAccess>]
module Foo8596 =
    let foo: Foo8596 = Foo8596.Foo Foo8595.foo

    let tryGetFoo (foo: Foo8596) : Foo8595 option =
        match foo with
        | Foo8596.Foo foo -> Some foo
        | Foo8596.Bar -> None
