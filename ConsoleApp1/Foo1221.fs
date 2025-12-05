namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1221 =
    | Foo of Foo1220
    | Bar

[<RequireQualifiedAccess>]
module Foo1221 =
    let foo: Foo1221 = Foo1221.Foo Foo1220.foo

    let tryGetFoo (foo: Foo1221) : Foo1220 option =
        match foo with
        | Foo1221.Foo foo -> Some foo
        | Foo1221.Bar -> None
