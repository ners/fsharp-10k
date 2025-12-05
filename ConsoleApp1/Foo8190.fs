namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8190 =
    | Foo of Foo8189
    | Bar

[<RequireQualifiedAccess>]
module Foo8190 =
    let foo: Foo8190 = Foo8190.Foo Foo8189.foo

    let tryGetFoo (foo: Foo8190) : Foo8189 option =
        match foo with
        | Foo8190.Foo foo -> Some foo
        | Foo8190.Bar -> None
