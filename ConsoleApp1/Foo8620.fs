namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8620 = Foo of Foo8619 | Bar

[<RequireQualifiedAccess>]
module Foo8620 =
    let foo: Foo8620 = Foo8620.Foo Foo8619.foo
