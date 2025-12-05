namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2487 =
    | Foo of Foo2486
    | Bar

[<RequireQualifiedAccess>]
module Foo2487 =
    let foo: Foo2487 = Foo2487.Foo Foo2486.foo

    let tryGetFoo (foo: Foo2487) : Foo2486 option =
        match foo with
        | Foo2487.Foo foo -> Some foo
        | Foo2487.Bar -> None
