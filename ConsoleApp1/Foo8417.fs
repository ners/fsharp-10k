namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8417 =
    | Foo of Foo8416
    | Bar

[<RequireQualifiedAccess>]
module Foo8417 =
    let foo: Foo8417 = Foo8417.Foo Foo8416.foo

    let tryGetFoo (foo: Foo8417) : Foo8416 option =
        match foo with
        | Foo8417.Foo foo -> Some foo
        | Foo8417.Bar -> None
