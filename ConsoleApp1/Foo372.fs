namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo372 =
    | Foo of Foo371
    | Bar

[<RequireQualifiedAccess>]
module Foo372 =
    let foo: Foo372 = Foo372.Foo Foo371.foo

    let tryGetFoo (foo: Foo372) : Foo371 option =
        match foo with
        | Foo372.Foo foo -> Some foo
        | Foo372.Bar -> None
