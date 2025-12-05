namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo506 =
    | Foo of Foo505
    | Bar

[<RequireQualifiedAccess>]
module Foo506 =
    let foo: Foo506 = Foo506.Foo Foo505.foo

    let tryGetFoo (foo: Foo506) : Foo505 option =
        match foo with
        | Foo506.Foo foo -> Some foo
        | Foo506.Bar -> None
