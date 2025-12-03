namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo962 = Foo of Foo961 | Bar

[<RequireQualifiedAccess>]
module Foo962 =
    let foo: Foo962 = Foo962.Foo Foo961.foo
