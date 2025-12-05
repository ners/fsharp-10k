namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8090 =
    | Foo of Foo8089
    | Bar

[<RequireQualifiedAccess>]
module Foo8090 =
    let foo: Foo8090 = Foo8090.Foo Foo8089.foo

    let tryGetFoo (foo: Foo8090) : Foo8089 option =
        match foo with
        | Foo8090.Foo foo -> Some foo
        | Foo8090.Bar -> None
