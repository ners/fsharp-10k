namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8928 = Foo of Foo8927 | Bar

[<RequireQualifiedAccess>]
module Foo8928 =
    let foo: Foo8928 = Foo8928.Foo Foo8927.foo
