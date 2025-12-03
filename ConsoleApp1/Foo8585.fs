namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8585 = Foo of Foo8584 | Bar

[<RequireQualifiedAccess>]
module Foo8585 =
    let foo: Foo8585 = Foo8585.Foo Foo8584.foo
