namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6348 =
    | Foo of Foo6347
    | Bar

[<RequireQualifiedAccess>]
module Foo6348 =
    let foo: Foo6348 = Foo6348.Foo Foo6347.foo

    let tryGetFoo (foo: Foo6348) : Foo6347 option =
        match foo with
        | Foo6348.Foo foo -> Some foo
        | Foo6348.Bar -> None
