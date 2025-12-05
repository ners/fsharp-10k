namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8271 =
    | Foo of Foo8270
    | Bar

[<RequireQualifiedAccess>]
module Foo8271 =
    let foo: Foo8271 = Foo8271.Foo Foo8270.foo

    let tryGetFoo (foo: Foo8271) : Foo8270 option =
        match foo with
        | Foo8271.Foo foo -> Some foo
        | Foo8271.Bar -> None
