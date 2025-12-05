namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8227 =
    | Foo of Foo8226
    | Bar

[<RequireQualifiedAccess>]
module Foo8227 =
    let foo: Foo8227 = Foo8227.Foo Foo8226.foo

    let tryGetFoo (foo: Foo8227) : Foo8226 option =
        match foo with
        | Foo8227.Foo foo -> Some foo
        | Foo8227.Bar -> None
