namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4073 = Foo of Foo4072 | Bar

[<RequireQualifiedAccess>]
module Foo4073 =
    let foo: Foo4073 = Foo4073.Foo Foo4072.foo
