namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8189 =
    | Foo of Foo8188
    | Bar

[<RequireQualifiedAccess>]
module Foo8189 =
    let foo: Foo8189 = Foo8189.Foo Foo8188.foo

    let tryGetFoo (foo: Foo8189) : Foo8188 option =
        match foo with
        | Foo8189.Foo foo -> Some foo
        | Foo8189.Bar -> None
