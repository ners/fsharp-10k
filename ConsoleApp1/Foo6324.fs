namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6324 =
    | Foo of Foo6323
    | Bar

[<RequireQualifiedAccess>]
module Foo6324 =
    let foo: Foo6324 = Foo6324.Foo Foo6323.foo

    let tryGetFoo (foo: Foo6324) : Foo6323 option =
        match foo with
        | Foo6324.Foo foo -> Some foo
        | Foo6324.Bar -> None
