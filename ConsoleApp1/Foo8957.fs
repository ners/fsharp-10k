namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8957 =
    | Foo of Foo8956
    | Bar

[<RequireQualifiedAccess>]
module Foo8957 =
    let foo: Foo8957 = Foo8957.Foo Foo8956.foo

    let tryGetFoo (foo: Foo8957) : Foo8956 option =
        match foo with
        | Foo8957.Foo foo -> Some foo
        | Foo8957.Bar -> None
