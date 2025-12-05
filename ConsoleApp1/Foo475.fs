namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo475 =
    | Foo of Foo474
    | Bar

[<RequireQualifiedAccess>]
module Foo475 =
    let foo: Foo475 = Foo475.Foo Foo474.foo

    let tryGetFoo (foo: Foo475) : Foo474 option =
        match foo with
        | Foo475.Foo foo -> Some foo
        | Foo475.Bar -> None
