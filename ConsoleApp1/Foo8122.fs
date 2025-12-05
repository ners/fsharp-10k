namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8122 =
    | Foo of Foo8121
    | Bar

[<RequireQualifiedAccess>]
module Foo8122 =
    let foo: Foo8122 = Foo8122.Foo Foo8121.foo

    let tryGetFoo (foo: Foo8122) : Foo8121 option =
        match foo with
        | Foo8122.Foo foo -> Some foo
        | Foo8122.Bar -> None
