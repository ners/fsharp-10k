namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8236 =
    | Foo of Foo8235
    | Bar

[<RequireQualifiedAccess>]
module Foo8236 =
    let foo: Foo8236 = Foo8236.Foo Foo8235.foo

    let tryGetFoo (foo: Foo8236) : Foo8235 option =
        match foo with
        | Foo8236.Foo foo -> Some foo
        | Foo8236.Bar -> None
