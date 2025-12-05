namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6227 =
    | Foo of Foo6226
    | Bar

[<RequireQualifiedAccess>]
module Foo6227 =
    let foo: Foo6227 = Foo6227.Foo Foo6226.foo

    let tryGetFoo (foo: Foo6227) : Foo6226 option =
        match foo with
        | Foo6227.Foo foo -> Some foo
        | Foo6227.Bar -> None
