namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2738 =
    | Foo of Foo2737
    | Bar

[<RequireQualifiedAccess>]
module Foo2738 =
    let foo: Foo2738 = Foo2738.Foo Foo2737.foo

    let tryGetFoo (foo: Foo2738) : Foo2737 option =
        match foo with
        | Foo2738.Foo foo -> Some foo
        | Foo2738.Bar -> None
