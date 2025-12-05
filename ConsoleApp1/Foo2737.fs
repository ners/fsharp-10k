namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2737 =
    | Foo of Foo2736
    | Bar

[<RequireQualifiedAccess>]
module Foo2737 =
    let foo: Foo2737 = Foo2737.Foo Foo2736.foo

    let tryGetFoo (foo: Foo2737) : Foo2736 option =
        match foo with
        | Foo2737.Foo foo -> Some foo
        | Foo2737.Bar -> None
