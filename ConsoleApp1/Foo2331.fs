namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2331 =
    | Foo of Foo2330
    | Bar

[<RequireQualifiedAccess>]
module Foo2331 =
    let foo: Foo2331 = Foo2331.Foo Foo2330.foo

    let tryGetFoo (foo: Foo2331) : Foo2330 option =
        match foo with
        | Foo2331.Foo foo -> Some foo
        | Foo2331.Bar -> None
