namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6329 =
    | Foo of Foo6328
    | Bar

[<RequireQualifiedAccess>]
module Foo6329 =
    let foo: Foo6329 = Foo6329.Foo Foo6328.foo

    let tryGetFoo (foo: Foo6329) : Foo6328 option =
        match foo with
        | Foo6329.Foo foo -> Some foo
        | Foo6329.Bar -> None
