namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo290 =
    | Foo of Foo289
    | Bar

[<RequireQualifiedAccess>]
module Foo290 =
    let foo: Foo290 = Foo290.Foo Foo289.foo

    let tryGetFoo (foo: Foo290) : Foo289 option =
        match foo with
        | Foo290.Foo foo -> Some foo
        | Foo290.Bar -> None
