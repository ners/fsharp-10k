namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2849 =
    | Foo of Foo2848
    | Bar

[<RequireQualifiedAccess>]
module Foo2849 =
    let foo: Foo2849 = Foo2849.Foo Foo2848.foo

    let tryGetFoo (foo: Foo2849) : Foo2848 option =
        match foo with
        | Foo2849.Foo foo -> Some foo
        | Foo2849.Bar -> None
