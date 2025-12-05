namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6152 =
    | Foo of Foo6151
    | Bar

[<RequireQualifiedAccess>]
module Foo6152 =
    let foo: Foo6152 = Foo6152.Foo Foo6151.foo

    let tryGetFoo (foo: Foo6152) : Foo6151 option =
        match foo with
        | Foo6152.Foo foo -> Some foo
        | Foo6152.Bar -> None
