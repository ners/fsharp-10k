namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6289 =
    | Foo of Foo6288
    | Bar

[<RequireQualifiedAccess>]
module Foo6289 =
    let foo: Foo6289 = Foo6289.Foo Foo6288.foo

    let tryGetFoo (foo: Foo6289) : Foo6288 option =
        match foo with
        | Foo6289.Foo foo -> Some foo
        | Foo6289.Bar -> None
