namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8172 =
    | Foo of Foo8171
    | Bar

[<RequireQualifiedAccess>]
module Foo8172 =
    let foo: Foo8172 = Foo8172.Foo Foo8171.foo

    let tryGetFoo (foo: Foo8172) : Foo8171 option =
        match foo with
        | Foo8172.Foo foo -> Some foo
        | Foo8172.Bar -> None
