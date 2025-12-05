namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo196 =
    | Foo of Foo195
    | Bar

[<RequireQualifiedAccess>]
module Foo196 =
    let foo: Foo196 = Foo196.Foo Foo195.foo

    let tryGetFoo (foo: Foo196) : Foo195 option =
        match foo with
        | Foo196.Foo foo -> Some foo
        | Foo196.Bar -> None
