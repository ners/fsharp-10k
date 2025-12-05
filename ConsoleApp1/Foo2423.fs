namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2423 =
    | Foo of Foo2422
    | Bar

[<RequireQualifiedAccess>]
module Foo2423 =
    let foo: Foo2423 = Foo2423.Foo Foo2422.foo

    let tryGetFoo (foo: Foo2423) : Foo2422 option =
        match foo with
        | Foo2423.Foo foo -> Some foo
        | Foo2423.Bar -> None
