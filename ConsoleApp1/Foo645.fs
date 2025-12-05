namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo645 =
    | Foo of Foo644
    | Bar

[<RequireQualifiedAccess>]
module Foo645 =
    let foo: Foo645 = Foo645.Foo Foo644.foo

    let tryGetFoo (foo: Foo645) : Foo644 option =
        match foo with
        | Foo645.Foo foo -> Some foo
        | Foo645.Bar -> None
