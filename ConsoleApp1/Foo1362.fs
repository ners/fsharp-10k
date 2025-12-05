namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1362 =
    | Foo of Foo1361
    | Bar

[<RequireQualifiedAccess>]
module Foo1362 =
    let foo: Foo1362 = Foo1362.Foo Foo1361.foo

    let tryGetFoo (foo: Foo1362) : Foo1361 option =
        match foo with
        | Foo1362.Foo foo -> Some foo
        | Foo1362.Bar -> None
