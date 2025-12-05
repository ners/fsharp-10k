namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6272 =
    | Foo of Foo6271
    | Bar

[<RequireQualifiedAccess>]
module Foo6272 =
    let foo: Foo6272 = Foo6272.Foo Foo6271.foo

    let tryGetFoo (foo: Foo6272) : Foo6271 option =
        match foo with
        | Foo6272.Foo foo -> Some foo
        | Foo6272.Bar -> None
