namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5222 =
    | Foo of Foo5221
    | Bar

[<RequireQualifiedAccess>]
module Foo5222 =
    let foo: Foo5222 = Foo5222.Foo Foo5221.foo

    let tryGetFoo (foo: Foo5222) : Foo5221 option =
        match foo with
        | Foo5222.Foo foo -> Some foo
        | Foo5222.Bar -> None
