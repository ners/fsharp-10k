namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo227 =
    | Foo of Foo226
    | Bar

[<RequireQualifiedAccess>]
module Foo227 =
    let foo: Foo227 = Foo227.Foo Foo226.foo

    let tryGetFoo (foo: Foo227) : Foo226 option =
        match foo with
        | Foo227.Foo foo -> Some foo
        | Foo227.Bar -> None
