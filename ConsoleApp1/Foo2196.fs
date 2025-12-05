namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2196 =
    | Foo of Foo2195
    | Bar

[<RequireQualifiedAccess>]
module Foo2196 =
    let foo: Foo2196 = Foo2196.Foo Foo2195.foo

    let tryGetFoo (foo: Foo2196) : Foo2195 option =
        match foo with
        | Foo2196.Foo foo -> Some foo
        | Foo2196.Bar -> None
