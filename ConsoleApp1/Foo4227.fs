namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4227 =
    | Foo of Foo4226
    | Bar

[<RequireQualifiedAccess>]
module Foo4227 =
    let foo: Foo4227 = Foo4227.Foo Foo4226.foo

    let tryGetFoo (foo: Foo4227) : Foo4226 option =
        match foo with
        | Foo4227.Foo foo -> Some foo
        | Foo4227.Bar -> None
