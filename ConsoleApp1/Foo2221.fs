namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2221 =
    | Foo of Foo2220
    | Bar

[<RequireQualifiedAccess>]
module Foo2221 =
    let foo: Foo2221 = Foo2221.Foo Foo2220.foo

    let tryGetFoo (foo: Foo2221) : Foo2220 option =
        match foo with
        | Foo2221.Foo foo -> Some foo
        | Foo2221.Bar -> None
