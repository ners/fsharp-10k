namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8096 =
    | Foo of Foo8095
    | Bar

[<RequireQualifiedAccess>]
module Foo8096 =
    let foo: Foo8096 = Foo8096.Foo Foo8095.foo

    let tryGetFoo (foo: Foo8096) : Foo8095 option =
        match foo with
        | Foo8096.Foo foo -> Some foo
        | Foo8096.Bar -> None
