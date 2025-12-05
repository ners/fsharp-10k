namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo216 =
    | Foo of Foo215
    | Bar

[<RequireQualifiedAccess>]
module Foo216 =
    let foo: Foo216 = Foo216.Foo Foo215.foo

    let tryGetFoo (foo: Foo216) : Foo215 option =
        match foo with
        | Foo216.Foo foo -> Some foo
        | Foo216.Bar -> None
