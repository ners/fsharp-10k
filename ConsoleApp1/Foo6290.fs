namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6290 =
    | Foo of Foo6289
    | Bar

[<RequireQualifiedAccess>]
module Foo6290 =
    let foo: Foo6290 = Foo6290.Foo Foo6289.foo

    let tryGetFoo (foo: Foo6290) : Foo6289 option =
        match foo with
        | Foo6290.Foo foo -> Some foo
        | Foo6290.Bar -> None
