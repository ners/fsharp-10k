namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6338 =
    | Foo of Foo6337
    | Bar

[<RequireQualifiedAccess>]
module Foo6338 =
    let foo: Foo6338 = Foo6338.Foo Foo6337.foo

    let tryGetFoo (foo: Foo6338) : Foo6337 option =
        match foo with
        | Foo6338.Foo foo -> Some foo
        | Foo6338.Bar -> None
