namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6151 =
    | Foo of Foo6150
    | Bar

[<RequireQualifiedAccess>]
module Foo6151 =
    let foo: Foo6151 = Foo6151.Foo Foo6150.foo

    let tryGetFoo (foo: Foo6151) : Foo6150 option =
        match foo with
        | Foo6151.Foo foo -> Some foo
        | Foo6151.Bar -> None
