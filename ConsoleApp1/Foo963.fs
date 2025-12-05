namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo963 =
    | Foo of Foo962
    | Bar

[<RequireQualifiedAccess>]
module Foo963 =
    let foo: Foo963 = Foo963.Foo Foo962.foo

    let tryGetFoo (foo: Foo963) : Foo962 option =
        match foo with
        | Foo963.Foo foo -> Some foo
        | Foo963.Bar -> None
