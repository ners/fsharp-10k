namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo424 =
    | Foo of Foo423
    | Bar

[<RequireQualifiedAccess>]
module Foo424 =
    let foo: Foo424 = Foo424.Foo Foo423.foo

    let tryGetFoo (foo: Foo424) : Foo423 option =
        match foo with
        | Foo424.Foo foo -> Some foo
        | Foo424.Bar -> None
