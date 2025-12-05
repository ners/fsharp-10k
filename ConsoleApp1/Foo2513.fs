namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2513 =
    | Foo of Foo2512
    | Bar

[<RequireQualifiedAccess>]
module Foo2513 =
    let foo: Foo2513 = Foo2513.Foo Foo2512.foo

    let tryGetFoo (foo: Foo2513) : Foo2512 option =
        match foo with
        | Foo2513.Foo foo -> Some foo
        | Foo2513.Bar -> None
