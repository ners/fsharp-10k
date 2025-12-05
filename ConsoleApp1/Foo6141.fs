namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6141 =
    | Foo of Foo6140
    | Bar

[<RequireQualifiedAccess>]
module Foo6141 =
    let foo: Foo6141 = Foo6141.Foo Foo6140.foo

    let tryGetFoo (foo: Foo6141) : Foo6140 option =
        match foo with
        | Foo6141.Foo foo -> Some foo
        | Foo6141.Bar -> None
