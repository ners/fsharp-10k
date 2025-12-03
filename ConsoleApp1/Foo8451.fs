namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8451 = Foo of Foo8450 | Bar

[<RequireQualifiedAccess>]
module Foo8451 =
    let foo: Foo8451 = Foo8451.Foo Foo8450.foo
