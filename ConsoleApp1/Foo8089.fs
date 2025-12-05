namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8089 =
    | Foo of Foo8088
    | Bar

[<RequireQualifiedAccess>]
module Foo8089 =
    let foo: Foo8089 = Foo8089.Foo Foo8088.foo

    let tryGetFoo (foo: Foo8089) : Foo8088 option =
        match foo with
        | Foo8089.Foo foo -> Some foo
        | Foo8089.Bar -> None
