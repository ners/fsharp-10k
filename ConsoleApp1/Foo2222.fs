namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2222 =
    | Foo of Foo2221
    | Bar

[<RequireQualifiedAccess>]
module Foo2222 =
    let foo: Foo2222 = Foo2222.Foo Foo2221.foo

    let tryGetFoo (foo: Foo2222) : Foo2221 option =
        match foo with
        | Foo2222.Foo foo -> Some foo
        | Foo2222.Bar -> None
