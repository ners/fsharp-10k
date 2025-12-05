namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8290 =
    | Foo of Foo8289
    | Bar

[<RequireQualifiedAccess>]
module Foo8290 =
    let foo: Foo8290 = Foo8290.Foo Foo8289.foo

    let tryGetFoo (foo: Foo8290) : Foo8289 option =
        match foo with
        | Foo8290.Foo foo -> Some foo
        | Foo8290.Bar -> None
