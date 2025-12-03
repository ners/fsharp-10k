namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8619 = Foo of Foo8618 | Bar

[<RequireQualifiedAccess>]
module Foo8619 =
    let foo: Foo8619 = Foo8619.Foo Foo8618.foo
