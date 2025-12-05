namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8091 =
    | Foo of Foo8090
    | Bar

[<RequireQualifiedAccess>]
module Foo8091 =
    let foo: Foo8091 = Foo8091.Foo Foo8090.foo

    let tryGetFoo (foo: Foo8091) : Foo8090 option =
        match foo with
        | Foo8091.Foo foo -> Some foo
        | Foo8091.Bar -> None
