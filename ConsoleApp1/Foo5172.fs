namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5172 =
    | Foo of Foo5171
    | Bar

[<RequireQualifiedAccess>]
module Foo5172 =
    let foo: Foo5172 = Foo5172.Foo Foo5171.foo

    let tryGetFoo (foo: Foo5172) : Foo5171 option =
        match foo with
        | Foo5172.Foo foo -> Some foo
        | Foo5172.Bar -> None
