namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6362 =
    | Foo of Foo6361
    | Bar

[<RequireQualifiedAccess>]
module Foo6362 =
    let foo: Foo6362 = Foo6362.Foo Foo6361.foo

    let tryGetFoo (foo: Foo6362) : Foo6361 option =
        match foo with
        | Foo6362.Foo foo -> Some foo
        | Foo6362.Bar -> None
