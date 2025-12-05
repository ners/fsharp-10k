namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2982 =
    | Foo of Foo2981
    | Bar

[<RequireQualifiedAccess>]
module Foo2982 =
    let foo: Foo2982 = Foo2982.Foo Foo2981.foo

    let tryGetFoo (foo: Foo2982) : Foo2981 option =
        match foo with
        | Foo2982.Foo foo -> Some foo
        | Foo2982.Bar -> None
