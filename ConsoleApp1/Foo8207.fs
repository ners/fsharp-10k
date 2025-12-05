namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8207 =
    | Foo of Foo8206
    | Bar

[<RequireQualifiedAccess>]
module Foo8207 =
    let foo: Foo8207 = Foo8207.Foo Foo8206.foo

    let tryGetFoo (foo: Foo8207) : Foo8206 option =
        match foo with
        | Foo8207.Foo foo -> Some foo
        | Foo8207.Bar -> None
