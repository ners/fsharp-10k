namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8979 =
    | Foo of Foo8978
    | Bar

[<RequireQualifiedAccess>]
module Foo8979 =
    let foo: Foo8979 = Foo8979.Foo Foo8978.foo

    let tryGetFoo (foo: Foo8979) : Foo8978 option =
        match foo with
        | Foo8979.Foo foo -> Some foo
        | Foo8979.Bar -> None
